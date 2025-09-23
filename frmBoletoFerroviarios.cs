namespace PryRoldanBoletosFerroviarios
{
    public partial class frmBoletoFerroviarios : Form
    {
        public frmBoletoFerroviarios()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            int distancia = 0;
            int dias = 0;
            Decimal total = 0;
            Decimal PrecioKm = 5;

            //  Convertir el texto de los MaskedTextBox a int usando int.TryParse
            if (!int.TryParse(mtbKm.Text, out distancia))
            {
                MessageBox.Show("Debe ingresar un valor numérico válido para los kilómetros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbKm.Focus();
                return;
            }

            if (!int.TryParse(mtbDias.Text, out dias))
            {
                MessageBox.Show("Debe ingresar un valor numérico válido para los días.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbDias.Focus();
                return;
            }

            if (dias < 1 || dias > 30)
            {
                MessageBox.Show("La cantidad de dias debe estar entre 1 y 30", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbDias.Focus();
                return;
            }

            total = (distancia * 2 * PrecioKm);

            if (distancia >= 100 && dias >= 7)
            {
                total = total / 2;
            }

            MessageBox.Show("Distancia:" + distancia + "Km\n" +
                "Dias de estancia: " + dias + "\n" + "Precio por km: " + PrecioKm + "\n" +
               "Precio ida y vuelta: " + total + "\n" + "Precio final: $ " + total);
        }

        private void mtbKm_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if (mtbKm.Text == "")
            {
                
            }
        }

        private void mtbDias_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            mtbKm.Clear();
            mtbDias.Clear();
            mtbKm.Focus();
            
        }
    }
}
