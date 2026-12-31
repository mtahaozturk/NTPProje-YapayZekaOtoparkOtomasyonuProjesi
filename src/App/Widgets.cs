using ParkVision;
#if DX
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraCharts;
#endif
namespace ParkVisionUI;
static class Widgets
{
    static object Satirlar(List<Kayit> data) => data.Select(k => new
    {
        Plaka = k.Plaka,
        Yer = k.Yer,
        Araç = k.Tür,
        Giriş = k.Giriş.ToString("dd.MM.yy  HH:mm"),
        Çıkış = k.Çıkış?.ToString("dd.MM.yy  HH:mm") ?? "İçeride",
        Tutar = k.Çıkış == null ? "—" : k.Abone ? "Abone" : k.TL.ToString("N0") + " TL"
    }).ToList();
#if DX
    public static void Yukle(Control grid,List<Kayit> data)=>((GridControl)grid).DataSource=Satirlar(data);
    public static Control Tablo(List<Kayit> data)
    {
        var grid=new GridControl();
        var v=new GridView(grid);
        grid.MainView=v;
        v.OptionsBehavior.Editable=false;
        v.OptionsView.ShowGroupPanel=false;
        v.OptionsView.ShowIndicator=false;
        v.OptionsView.ColumnAutoWidth=true;
        v.RowHeight=39;
        v.ColumnPanelRowHeight=40;
        v.Appearance.HeaderPanel.ForeColor=Color.FromArgb(44,75,153);
        v.Appearance.Row.ForeColor=Color.FromArgb(16,29,56);
        v.Appearance.Row.Font=new Font("Segoe UI",10);
        v.Appearance.HeaderPanel.Font=new Font("Segoe UI",10,FontStyle.Bold);
        Yukle(grid,data);return grid;
    }
    public static Control Grafik(Dictionary<string,int> data)
    {
        var chart=new ChartControl();
        var series=new Series("Toplam",ViewType.Bar);
        foreach(var p in data)series.Points.Add(new SeriesPoint(p.Key,(double)p.Value));
        series.View.Color=Color.FromArgb(51,91,246);
        series.LabelsVisibility=DevExpress.Utils.DefaultBoolean.True;
        chart.Series.Add(series);
        chart.Legend.Visibility=DevExpress.Utils.DefaultBoolean.False;
        return chart;
    }
#else
    public static void Yukle(Control control, List<Kayit> data)
    {
        var grid = (DataGridView)control;
        grid.DataSource = Satirlar(data);
        if (grid.Columns.Count == 6)
        {
            grid.Columns[3].FillWeight = 144; grid.Columns[4].FillWeight = 144; grid.Columns[1].FillWeight = 56;
        }
        grid.ClearSelection();
    }
    public static Control Tablo(List<Kayit> data)
    {
        var grid = new DataGridView
        {
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(230, 235, 245),
            EnableHeadersVisualStyles = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            Font = new Font("Segoe UI", 10)
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 83, 138);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(16, 29, 56);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 236, 255);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 71, 190);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 255);
        grid.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        grid.DataBindingComplete += (_, _) =>
        {
            if (grid.Columns.Count == 6)
            {
                grid.Columns[3].FillWeight = 144; grid.Columns[4].FillWeight = 144; grid.Columns[1].FillWeight = 56;
            }
            grid.ClearSelection();
        };
        grid.CellFormatting += (_, v) =>
        {
            if (v.ColumnIndex == 4 && v.Value?.ToString() == "İçeride") v.CellStyle!.ForeColor = Color.FromArgb(0, 134, 97);
        };
        grid.ColumnHeadersHeight = 44; grid.RowTemplate.Height = 42;
        Yukle(grid, data); return grid;
    }
#endif
}
