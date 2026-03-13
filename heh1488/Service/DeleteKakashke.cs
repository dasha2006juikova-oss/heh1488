using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using heh1488.service;

namespace heh1488.Service
{
    internal class DeleteKakashke
    {
        public static void DeletePartnter(int partId)
        {
            try
            {
                using var db = new connect();
                var part = db.Partnerz.Find(partId);
                if (part != null)
                {
                    db.Partnerz.Remove(part);
                    db.SaveChanges();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("5");
            }
        }
    }
}
