using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;

namespace AppFutbol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            await BuscarEquipo();
        }

        private async Task BuscarEquipo()
        {
            string equipoBuscado =
            txtEquipo.Text.Trim();

            if (string.IsNullOrEmpty(equipoBuscado))
            {
                MessageBox.Show("Ingrese un equipo");
                return;
            }

            string url =
            "https://api.football-data.org/v4/competitions/PD/teams";

            using (HttpClient cliente = new HttpClient())
            {
                cliente.DefaultRequestHeaders.Add(
                    "X-Auth-Token",
                    "01be693688c54972848d983d4ab75405");

                HttpResponseMessage respuesta =
                await cliente.GetAsync(url);

                string json =
                await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    TeamResponse datos =
                    JsonConvert.DeserializeObject<TeamResponse>(json);

                    Team equipo =
                    datos.teams.FirstOrDefault(t =>
                        t.name.ToLower().Contains(
                        equipoBuscado.ToLower()));

                    if (equipo == null)
                    {
                        MessageBox.Show("Equipo no encontrado");
                        return;
                    }

                    lblNombre.Text =
                    "Equipo: " +
                    equipo.name;

                    lblFundacion.Text =
                    "Fundado en: " +
                    equipo.founded;

                    lblEstadio.Text =
                    equipo.venue;

                    lblEntrenador.Text =
                    "Entrenador: " +
                    equipo.coach.name;

                    picEscudo.Image = null;

                    if (!string.IsNullOrEmpty(equipo.crest))
                    {
                        picEscudo.LoadAsync(
                            equipo.crest);
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Error API: " +
                        respuesta.StatusCode);
                }
            }
        }
    }
}
