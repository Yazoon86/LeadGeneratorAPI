namespace LeadGenerator.Models.Generics
{
    public class AppSettings
    {
        public string VirtualPicDir { get => virtualPicDir; set => virtualPicDir = value; }
        private string virtualPicDir = "";
        public string PhysicalPicPath { get => physicalPicPath; set => physicalPicPath = value; }
        private string physicalPicPath = "";

        public string ShopsSubDir { get => shopsSubDir; set => shopsSubDir = value; }
        private string shopsSubDir = "";

        public string UserSubDir { get => userSubDir; set => userSubDir = value; }
        private string userSubDir = "";

        public string CustomersSubDir { get => customersSubDir; set => customersSubDir = value; }
        private string customersSubDir = "";

        public string MetalAPIURI { get => metalAPIURI; set => metalAPIURI = value; }
        private string metalAPIURI = "";

        public string MetalAPIVersion { get => metalAPIVersion; set => metalAPIVersion = value; }
        private string metalAPIVersion = "";

        public string MetalAPIEndpoint { get => metalAPIEndpoint; set => metalAPIEndpoint = value; }
        private string metalAPIEndpoint = "";

        public string MetalAPIEndpointType { get => metalAPIEndpointType; set => metalAPIEndpointType = value; }
        private string metalAPIEndpointType = "";

        public string ServerAddress { get => serverAddress; set => serverAddress = value; }
        private string serverAddress = "";

        public int Port { get => port; set => port = value; }
        private int port = 0;

        public string InitialCatalog { get => initialCatalog; set => initialCatalog = value; }
        private string initialCatalog = "";

        public string GoldAPIURI { get => goldAPIURI; set => goldAPIURI = value; }
        private string goldAPIURI = "";

        public string InitialCatalog2 { get => initialCatalog2; set => initialCatalog2 = value; }
        private string initialCatalog2 = "";

        public string UserName { get => userName; set => userName = value; }
        private string userName = "";

        public string Password { get => password; set => password = value; }
        private string password = "";
    }
}
