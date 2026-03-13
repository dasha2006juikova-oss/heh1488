using heh1488.models;
using heh1488.service;

namespace heh1488.forms
{
    public partial class PartCardShow : Form
    {
        private FlowLayoutPanel PartCard;
        public PartCardShow()
        {
            InitializeComponent();

            this.PartCard = new FlowLayoutPanel();
            this.PartCard.Dock = DockStyle.Fill;
            this.PartCard.AutoScroll = true;
            this.PartCard.FlowDirection = FlowDirection.LeftToRight;
            this.PartCard.WrapContents = true;
            this.PartCard.Margin = new Padding(10);

            this.groupBox1.Controls.Add(this.PartCard);

            LoadData();
        }

        private void LoadData()
        {
            PartCard.Controls.Clear();
            var load = getKakashkeee.GetPartners();


            foreach ( var partner in load )
            {
                var pCard = new PartCard();

                pCard.Partner = partner;

                int idPart = partner.Id;
                pCard.typeNname.Text = $"{partner.typePartner} | {partner.namePartner} {partner.surNamePartner}";
                pCard.phone.Text = partner.phonePartner;
                pCard.rate.Text = partner.rate.ToString();

                pCard.Width = PartCard.ClientSize.Width - 40;
                pCard.Margin = new Padding(10);

                PartCard.Controls.Add(pCard);

                pCard.DoubleClick += PCard_DoubleClick;
            }
        }

        private void PCard_DoubleClick(object? sender, EventArgs e)
        {
            var editForm = new editPart
                (
                idPart: (sender as PartCard).Partner.Id,
                typePart: (sender as PartCard).Partner.typePartner,
                namePart: (sender as PartCard).Partner.namePartner,
                surnamePart: (sender as PartCard).Partner.surNamePartner,
                emailPart: (sender as PartCard).Partner.emailPartner,
                phonePart: (sender as PartCard).Partner.phonePartner,
                urAdress: (sender as PartCard).Partner.UrAddresPartner,
                INN: (sender as PartCard).Partner.INN,
                rate: (sender as PartCard).Partner.rate
                );
            editForm.ShowDialog();
        }
    }
}
