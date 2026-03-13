using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using heh1488.models;
using Microsoft.EntityFrameworkCore;

namespace heh1488.service
{
    internal class EditPartner
    {
        public static void EditPart
            (
            int idPar,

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
                var editPart = new Partners
                {
                    Id = idPar,
                    typePartner = typePart,
                    namePartner = namePart,
                    surNamePartner = surnamePart,
                    emailPartner = emailPart,
                    phonePartner = phonePart,
                    UrAddresPartner = urAdress,
                    INN = INN,
                    rate = rate
                };
                db.Update(editPart);
                db.SaveChanges();
            }
            catch (Exception e)
            {
                MessageBox.Show($"{e}");
            }
        }
    }
}
