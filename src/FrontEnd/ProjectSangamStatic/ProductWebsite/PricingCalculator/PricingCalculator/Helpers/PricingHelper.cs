using System;
using System.Collections.Generic;
using System.Linq;
using PricingCalculator.Models;

namespace PricingCalculator.Helpers
{
    public class PricingHelper
    {
        public static readonly Dictionary<AppServiceTier, double> AppServiceCostPerMonthMap = new Dictionary<AppServiceTier, double> {
            { AppServiceTier.S1, 72 },
            { AppServiceTier.S2, 144 },
            { AppServiceTier.S3, 288 },
            { AppServiceTier.P1V2, 144 },
            { AppServiceTier.P2V2, 288 },
            { AppServiceTier.P3V2, 572 },
            { AppServiceTier.P1V3, 246.96 },
            { AppServiceTier.P2V3, 493.92 },
            { AppServiceTier.P3V3, 987 },
        };

        public static readonly Dictionary<SQLTier, double> SQLCostPerMonthMap = new Dictionary<SQLTier, double> {
            { SQLTier.S0, 14.72 },
            { SQLTier.S1, 29.43 },
            { SQLTier.S2, 73.61 },
            { SQLTier.S3, 147.18 },
            { SQLTier.S4, 294.37 },
            { SQLTier.S6, 588.75 },
            { SQLTier.S7, 1177.49 },
            { SQLTier.S9, 2354.98 },
            { SQLTier.S12, 4415.59 },

            { SQLTier.P1, 456.25 },
            { SQLTier.P2, 912.5001 },
            { SQLTier.P4, 1825 },
            { SQLTier.P6, 3650 },
            { SQLTier.P11, 6868.3876 },
            { SQLTier.P15, 15698.8934 }
        };

        public static readonly Dictionary<RedisTier, double> RedisCostPerMonthMap = new Dictionary<RedisTier, double> {
            { RedisTier.C1, 100 },
            { RedisTier.P1WithReplica, 600 }
        };

        public CostDetails GetPricing(long monthlyActiveUsers, int watchedVideos, int numofVideos, MCTPlan plan, OrganizationType organizationType, Redundancy redundancy, bool isDREnabled)
        {
            CostDetails cost = new CostDetails();

            AppServiceTier appServiceTierToUse = (plan == MCTPlan.Standard) ? AppServiceTier.P1V3 : AppServiceTier.P2V3;
            RedisTier redisTierToUse = (redundancy == Redundancy.LRS) ? RedisTier.C1 : RedisTier.P1WithReplica;
            SQLTier sqlTierToUse;
            if (plan == MCTPlan.Standard)
            {
                if (redundancy == Redundancy.LRS)
                {
                    sqlTierToUse = SQLTier.S4;
                }
                else
                {
                    sqlTierToUse = SQLTier.P2;
                }
            }
            else
            {
                if (redundancy == Redundancy.LRS)
                {
                    sqlTierToUse = SQLTier.S9;
                }
                else
                {
                    sqlTierToUse = SQLTier.P11;
                }
            }

            double appServiceCost = AppServiceCostPerMonthMap[appServiceTierToUse];
            if(isDREnabled == true)
            {
                appServiceCost += AppServiceCostPerMonthMap[AppServiceTier.S1];
            }

            double sqlCost = SQLCostPerMonthMap[sqlTierToUse];
            double redisCost = RedisCostPerMonthMap[redisTierToUse];

            cost.SQLTierUsed = sqlTierToUse.ToString();
            cost.RedisTierUsed = redisTierToUse.ToString();
            cost.AppServiceTierUsed = appServiceTierToUse.ToString();


            // License Fee Calculation
            cost.LicenseFee = organizationType == OrganizationType.Commercial ? 800 : 400;

            /* Azure Front DOor Cost Calculation
             * 
             * 1. Standard per unit per month cost of $20 for Azure Front Door Managed Ruleset
             * 2. Routing Cost = (Per hour cost for 1 routing rule) * (Total hours in a month)
             */
            double azureFrontDoorCost = 20 + (0.03 * 24 * 30);

            /* Media Streaming Cost Calculation
             * Encoding Cost = 
             *                  Total number of videos * 
             *                  Length of each video(on Avg. 5 min) * 
             *                  Encoding multiplier(6: 1 UHD, 1HD, 4 SD) * 
             *                  Encoding cost per minute($0.017 for S3 tier of Media Service)
             *                  
             *  Protection Cost = Total number of videos * Cost of 1 AES key($0.001)
             *  
             *  Media Reserved Unit Cost = 
             *                             Total number of videos * 
             *                             Length of each video(on Avg. 5 min) * 
             *                             Per hour media reserved unit cost
             *                             
             *  CDN Traffic Cost = 
             *                      Monthly active Users *
             *                      Minutes of video per user per month *
             *                      Video size in MB per minute(10) *
             *                      Per GB content streaming cost / 1000
             */
            double videoEncodingCost = numofVideos * 5 * 6 * 0.017;
            double videoProtectionCost = numofVideos * 0.001;
            double mediaReservedUnitCostForVideoUpload = (numofVideos * 5 * 0.08) / 60;
            double cdnTrafficCost = monthlyActiveUsers * watchedVideos * 10 * (0.16 / 1000);

            cost.VideoStreamingCost = Convert.ToInt32(videoEncodingCost + videoProtectionCost + mediaReservedUnitCostForVideoUpload + cdnTrafficCost);

            // Media Reserved Unit Cost for hosting videos = (Per hour cost for S1 media reserved units - $0.02) * (Total hours in a month)
            double mediaServiceHostingCost = 0.02 * 24 * 30;

            // Video Storage cost = (Total video content on the platform in GB) * (Storage cost per month per GB)
            double videoStorageCost = numofVideos * 5 /*Average mins*/ * 10 /*Average MB per minute*/ * 6 /*Encoding Multiplier*/ * 0.195 / 1000;

            // Key-vault Cost = (((Monthly active Users) * (Average number of logins per month: 3) * (Average number of transactions per user per login: 5) * (Certificate operation transaction cost for 10000 transactions: $0.03/10000) 
            double keyVaultCost = monthlyActiveUsers * 3 * 5 * 0.03 / 10000;

            if(redundancy == Redundancy.ZRS) {
                cost.PlatformHostingCost = Convert.ToInt32(videoStorageCost + ( 3 * appServiceCost) + (3 * sqlCost) + redisCost + mediaServiceHostingCost + azureFrontDoorCost + keyVaultCost);
            } else {
                cost.PlatformHostingCost = Convert.ToInt32(videoStorageCost + appServiceCost + sqlCost + redisCost + mediaServiceHostingCost + azureFrontDoorCost + keyVaultCost);
            }
            // cost.TotalAzureConsumption = cost.PlatformHostingCost + cost.VideoStreamingCost + cost.LicenseFee;
            cost.TotalAzureConsumption = cost.PlatformHostingCost + cost.VideoStreamingCost;
            
            return cost;
        }

        private int getCeilKeyIndex(List<long> keys, long number)
        {
            int index = 0;
            while( index < keys.Count && keys[index] < number)
            {
                index++;
            }

            return index;
        }
    }
}
