namespace PryRoldanBoletosFerroviarios
{
    public partial class frmBoletoFerroviarios : Form
    {
        public frmBoletoFerroviarios()
        {
            InitializeComponent();
        }

        // Estructura para los datos de los pasajes
        struct Pasajes
        {
            public int distancia;
            public int dias;
            public decimal precioKm;
            public decimal total;
        }

        // Vector 
        Pasajes[] vectorPasajes = new Pasajes[15];
        int indice = 0;

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            int distancia = 0;
            int dias = 0;
            decimal total = 0;
            decimal PrecioKm = 5;

            // Validaciones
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
                MessageBox.Show("La cantidad de días debe estar entre 1 y 30.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbDias.Focus();
                return;
            }

            // Cálculo
            total = distancia * 2 * PrecioKm;

            if (distancia >= 100 && dias >= 7)
            {
                total = total / 2;
            }

            // Guardar en el vector
            if (indice < 15)
            {
                vectorPasajes[indice].distancia = distancia;
                vectorPasajes[indice].dias = dias;
                vectorPasajes[indice].precioKm = PrecioKm;
                vectorPasajes[indice].total = total;

                
                lblResultados.Text += $"Pasaje {indice + 1}: " +
                                      $"Distancia: {distancia} km | " +
                                      $"Días: {dias} | " +
                                      $"Precio/Km: ${PrecioKm} | " +
                                      $"Total: ${total}\n";

                indice++;
            }
            else
            {
                MessageBox.Show("Se alcanzó el límite máximo de pasajes (15).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

           
            mtbKm.Clear();
            mtbDias.Clear();
            mtbKm.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            mtbKm.Clear();
            mtbDias.Clear();
            lblResultados.Text = "";
            indice = 0;
            mtbKm.Focus();
        }
    }
}
