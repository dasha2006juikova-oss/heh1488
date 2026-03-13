using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using heh1488.models;

namespace heh1488.service
{
    internal class AddPartner
    {
        public static void AddPart
            (
            string typePart,
            string namePart,

            string surnamePart,
            string emailPart,

            string phonePart,
            string urAdress,

            long INN,
            int rate
            )
        {
            try
            {
                using var db = new connect();
                var newPart = new Partners
                {
                    typePartner = typePart,
                    namePartner = namePart,
                    surNamePartner = surnamePart,
                    emailPartner = emailPart,
                    phonePartner = phonePart,
                    UrAddresPartner = urAdress,
                    INN = INN,
                    rate = rate
                };
                db.Partnerz.Add(newPart);
                db.SaveChanges();
            }
            catch (Exception e)
            {
                MessageBox.Show($"{e}");
            }
        }
    }
}
