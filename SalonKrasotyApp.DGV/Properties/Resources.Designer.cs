namespace SalonKrasotyApp.Properties
{
    
    internal class Resources
    {
        private static System.Resources.ResourceManager resourceMan;

        internal static System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (resourceMan == null)
                {
                    resourceMan = new System.Resources.ResourceManager(
                        "SalonKrasotyApp.Properties.Resources", typeof(Resources).Assembly);
                }
                return resourceMan;
            }
        }

        
        internal static System.Drawing.Bitmap beauty_logo
        {
            get { return (System.Drawing.Bitmap)ResourceManager.GetObject("beauty_logo", null); }
        }
    }
}
