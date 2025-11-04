namespace BaseAlturaSuperficie20095036
{
    public partial class MainPage : ContentPage
    {

        private readonly LocalDbService _dbService;
        private int _editResultadoId;

        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            // Carga inicial de datos de forma segura
            // Asumiendo que el modelo Resultado se adaptó (ver sección 3)
            Task.Run(async () => ListView.ItemsSource = await _dbService.GetResultado());
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            
        }

        private async void calcularAreaBtn_Clicked(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los Entry: Base y Altura
            if (!double.TryParse(EntryBase.Text, out double baseTriangulo) || !double.TryParse(EntryAltura.Text, out double alturaTriangulo))
            {
                // Manejar error si la entrada no es un número.
                await DisplayAlert("Error de Entrada", "Por favor, ingrese números válidos para la base y la altura.", "OK");
                return;
            }

            // 2. Calcular el Área: Área = (Base * Altura) / 2
            double area = (baseTriangulo * alturaTriangulo) / 2;
            string areaTexto = area.ToString("F2"); // Convierte el resultado a texto con 2 decimales para claridad

            // 3. Mostrar el resultado del área en el Label
            LabelArea.Text = $"Área: {areaTexto}";

            // 4. Lógica de CRUD (Crear/Actualizar)
            // Se asume que la clase Resultado fue modificada para Base, Altura y Area
            if (_editResultadoId == 0)
            {
                // Crea un nuevo registro
                await _dbService.Create(new Resultado
                {
                    Base = EntryBase.Text,
                    Altura = EntryAltura.Text,
                    Area = areaTexto // Usa el resultado calculado
                });
            }
            else
            {
                // Edita registro
                await _dbService.Update(new Resultado
                {
                    Id = _editResultadoId,
                    Base = EntryBase.Text,
                    Altura = EntryAltura.Text,
                    Area = areaTexto // Usa el resultado calculado
                });
                _editResultadoId = 0;
            }

            // 5. Limpiar los campos de entrada
            EntryBase.Text = string.Empty;
            EntryAltura.Text = string.Empty;
            // El LabelArea ya tiene el resultado, pero lo dejamos visible temporalmente.

            // 6. Recargar la lista
            ListView.ItemsSource = await _dbService.GetResultado();
        }
    

        private async void ListView_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            // Deselecciona el ítem para evitar que siga resaltado
            ((ListView)sender).SelectedItem = null;

            var resultado = ((Resultado)e.Item);
            var action = await DisplayActionSheet("Acción", "Cancelar", null, "Editar", "Eliminar");

            switch (action)
            {
                case "Editar":
                    _editResultadoId = resultado.Id;
                    EntryBase.Text = resultado.Base;
                    EntryAltura.Text = resultado.Altura;
                    LabelArea.Text = resultado.Area;
                    break;

                case "Eliminar":
                    await _dbService.Delete(resultado);
                    ListView.ItemsSource = await _dbService.GetResultado();
                    break;
            }
        }
    }
}


