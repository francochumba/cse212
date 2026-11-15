public class FeatureCollection
{
    public string? type { get; set; }
    public Metadata? metadata { get; set; }
    public Feature[]? features { get; set; }

    // TODO Problem 5 - ADD YOUR CODE HERE
    // Create additional classes as necessary
    public class Metadata
    {
        public long? generated { get; set; }
        public string? url { get; set; }
        public string? title { get; set; }
        public string? api { get; set; }
        public int? count { get; set; }
        public int? status { get; set; }
    }
    public double[]? Bbox { get; set; }
    
    public class Feature
    {
        public Properties? properties { get; set; }
        public Geometry? geometry { get; set; }
        public string? type { get; set; }
        public class Properties
        {
            public double? Mag { get; set; }
            public string? Place { get; set; }
            public long Time { get; set; }
            public long Updated { get; set; }
            public int? Tz { get; set; }
            public string? Url { get; set; }
            public string? Detail { get; set; }
            public int? Felt { get; set; }
            public double? Cdi { get; set; }
            public double? Mmi { get; set; }
            public string? Alert { get; set; }
            public string? Status { get; set; }
            public int Tsunami { get; set; }
            public int Sig { get; set; }
            public string? Net { get; set; }
            public string? Code { get; set; }
            public string? Ids { get; set; }
            public string? Sources { get; set; }
            public string? Types { get; set; }
            public int? Nst { get; set; }
            public double? Dmin { get; set; }
            public double? Rms { get; set; }
            public double? Gap { get; set; }
            public string? MagType { get; set; }
            public string? Type { get; set; }
        }
    
        public class Geometry
        {
            public double[]? coordinates { get; set; }
            public string? type { get; set; }
    
        }
        public string? id { get; set; }
    }
    
    
}