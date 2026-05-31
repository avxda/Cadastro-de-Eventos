using MauiEventos.Models;

namespace MauiEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    // Atualiza o label de participantes conforme o Stepper muda
    private void OnParticipantesChanged(object sender, ValueChangedEventArgs e)
    {
        lbl_participantes.Text = ((int)e.NewValue).ToString();
    }

    // Botão principal: valida, cria o objeto Evento e navega para ResumoEvento
    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        try
        {
            // --- Validações ---
            if (string.IsNullOrWhiteSpace(ent_nome.Text))
            {
                await DisplayAlert("Campo obrigatório", "Informe o nome do evento.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ent_local.Text))
            {
                await DisplayAlert("Campo obrigatório", "Informe o local do evento.", "OK");
                return;
            }

            if (!double.TryParse(ent_custo.Text?.Replace(",", "."),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double custo) || custo < 0)
            {
                await DisplayAlert("Valor inválido", "Informe um custo por participante válido.", "OK");
                return;
            }

            DateTime inicio = dtpck_inicio.Date;
            DateTime termino = dtpck_termino.Date;

            if (termino <= inicio)
            {
                await DisplayAlert("Datas inválidas",
                    "A data de término deve ser posterior à data de início.", "OK");
                return;
            }

            // --- Monta a model Evento ---
            Evento novoEvento = new Evento
            {
                NomeEvento = ent_nome.Text.Trim(),
                LocalEvento = ent_local.Text.Trim(),
                NumeroParticipantes = (int)stp_participantes.Value,
                CustoPorParticipante = custo,
                DataInicio = inicio,
                DataTermino = termino
            };

            // --- Navega para ResumoEvento passando o Evento via BindingContext ---
            await Navigation.PushAsync(new ResumoEvento
            {
                BindingContext = novoEvento
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro inesperado", ex.Message, "OK");
        }
    }

    // Limpa todos os campos do formulário
    private void OnLimparClicked(object sender, EventArgs e)
    {
        ent_nome.Text = string.Empty;
        ent_local.Text = string.Empty;
        ent_custo.Text = string.Empty;
        stp_participantes.Value = 1;
        lbl_participantes.Text = "1";
        dtpck_inicio.Date = DateTime.Today;
        dtpck_termino.Date = DateTime.Today;
    }
}
