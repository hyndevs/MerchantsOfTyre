using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using MerchantsOfTyre.Sim.Data;

namespace MerchantsOfTyre.Sim.Economy
{
    /// <summary>
    /// Pure C# JSON loader, validator, and query repository for Tier 1 commodities.
    /// </summary>
    public sealed class CommodityDatabase
    {
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            IncludeFields = true,
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly List<CommodityDef> _commodities;
        private readonly Dictionary<string, CommodityDef> _byId;
        private readonly string[] _marketIndexOrder;

        private CommodityDatabase(
            int schemaVersion,
            string currencyNote,
            string[] marketIndexOrder,
            List<CommodityDef> commodities,
            Dictionary<string, CommodityDef> byId)
        {
            SchemaVersion = schemaVersion;
            CurrencyNote = currencyNote;
            _marketIndexOrder = marketIndexOrder;
            _commodities = commodities;
            _byId = byId;
        }

        public int SchemaVersion { get; }
        public string CurrencyNote { get; }
        public IReadOnlyList<string> MarketIndexOrder => _marketIndexOrder;
        public IReadOnlyList<CommodityDef> All => _commodities;
        public int Count => _commodities.Count;

        public static CommodityDatabase LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path must not be null or empty.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Commodity seed file not found: '{filePath}'.", filePath);
            }

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            return LoadFromJson(json);
        }

        public static CommodityDatabase LoadFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("JSON content must not be null or empty.", nameof(json));
            }

            CommoditySeedFile seedFile = JsonSerializer.Deserialize<CommoditySeedFile>(json, SerializerOptions);
            return FromSeedFile(seedFile);
        }

        public static CommodityDatabase FromSeedFile(CommoditySeedFile seedFile)
        {
            if (seedFile == null)
            {
                throw new InvalidDataException("Deserialized commodity seed file was null.");
            }

            if (seedFile.commodities == null)
            {
                throw new InvalidDataException("Commodity seed file is missing the 'commodities' array.");
            }

            var list = new List<CommodityDef>(seedFile.commodities.Length);
            var byId = new Dictionary<string, CommodityDef>(seedFile.commodities.Length, StringComparer.Ordinal);

            for (int i = 0; i < seedFile.commodities.Length; i++)
            {
                CommodityDef source = seedFile.commodities[i];
                if (source == null)
                {
                    throw new InvalidDataException($"Commodity entry at index {i} is null.");
                }

                if (string.IsNullOrWhiteSpace(source.id))
                {
                    throw new InvalidDataException($"Commodity entry at index {i} has a null or empty 'id'.");
                }

                if (byId.ContainsKey(source.id))
                {
                    throw new InvalidDataException($"Duplicate commodity id '{source.id}' found in seed data.");
                }

                if (source.marketPricesPrutah == null || source.marketPricesPrutah.Length != 5)
                {
                    throw new InvalidDataException(
                        $"Commodity '{source.id}' must define exactly 5 marketPricesPrutah values [M-1, M0, M+1, M+2, M+3].");
                }

                var copy = CloneCommodity(source);
                list.Add(copy);
                byId.Add(copy.id, copy);
            }

            string[] marketOrder = seedFile.marketIndexOrder != null
                ? (string[])seedFile.marketIndexOrder.Clone()
                : new[] { "M-1", "M0", "M+1", "M+2", "M+3" };

            return new CommodityDatabase(
                seedFile.schemaVersion,
                seedFile.currencyNote ?? string.Empty,
                marketOrder,
                list,
                byId);
        }

        public CommoditySeedFile ToSeedFile()
        {
            var exported = new CommodityDef[_commodities.Count];
            for (int i = 0; i < _commodities.Count; i++)
            {
                exported[i] = CloneCommodity(_commodities[i]);
            }

            return new CommoditySeedFile
            {
                schemaVersion = SchemaVersion,
                currencyNote = CurrencyNote,
                marketIndexOrder = (string[])_marketIndexOrder.Clone(),
                commodities = exported
            };
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(ToSeedFile(), SerializerOptions);
        }

        public void SaveToFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path must not be null or empty.", nameof(filePath));
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = ToJson();
            File.WriteAllText(filePath, json, new UTF8Encoding(false));
        }

        public bool TryGetById(string id, out CommodityDef commodity)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                commodity = null;
                return false;
            }

            return _byId.TryGetValue(id, out commodity);
        }

        public CommodityDef GetById(string id)
        {
            if (!TryGetById(id, out CommodityDef commodity))
            {
                throw new KeyNotFoundException($"Commodity '{id}' was not found in CommodityDatabase.");
            }

            return commodity;
        }

        public IReadOnlyList<CommodityDef> GetByZone(MarketZone zone)
        {
            var results = new List<CommodityDef>();
            for (int i = 0; i < _commodities.Count; i++)
            {
                if (_commodities[i].originZone == zone)
                {
                    results.Add(_commodities[i]);
                }
            }

            return results;
        }

        private static CommodityDef CloneCommodity(CommodityDef source)
        {
            return new CommodityDef
            {
                id = source.id,
                displayName = source.displayName,
                originZone = source.originZone,
                primaryUses = source.primaryUses,
                baseBuyPrutah = source.baseBuyPrutah,
                baseSellPrutah = source.baseSellPrutah,
                marketPricesPrutah = (int[])source.marketPricesPrutah.Clone(),
                baseDailyStock = source.baseDailyStock
            };
        }
    }
}
