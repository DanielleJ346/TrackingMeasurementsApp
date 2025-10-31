using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace TrackingMeasurementsApp
{
    public class SiteConfig
    {
        // Static property to get the database connection string
        public static string ConnectionString
        {
            get
            {
                // Reads the connection string from web.config
                return ConfigurationManager.ConnectionStrings["MeasurementAppDB"].ConnectionString;
            }
        }
    }
}