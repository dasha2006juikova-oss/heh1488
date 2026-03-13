using heh1488.models;

namespace heh1488.service
{
    public class getKakashkeee
    {
        public static List<Partners> GetPartners()
        {
            using var db = new connect();
            var partnerz = db.Partnerz.ToList();

            return partnerz;
        }
    }
}
