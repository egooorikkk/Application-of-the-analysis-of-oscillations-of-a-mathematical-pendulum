using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;

namespace PendulumAnalyzer
{
    public class DataExporter
    {
        public void ExportToExcel(DataGridView dataGridView)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста. Сначала выполните расчет.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                // Создание COM-объекта Excel
                excelApp = new Excel.Application();
                excelApp.Visible = false; // Скрыть приложение Excel
                workbook = excelApp.Workbooks.Add();
                worksheet = workbook.ActiveSheet;

                // Заполнение заголовков для всех столбцов
                worksheet.Cells[1, 1] = "Время (с)";
                worksheet.Cells[1, 2] = "Угол (рад)";
                worksheet.Cells[1, 3] = "Потенц. энергия (Дж)";
                worksheet.Cells[1, 4] = "Кинет. энергия (Дж)";
                worksheet.Cells[1, 5] = "Общая энергия (Дж)";

                // Заполнение данных из DataGridView для всех столбцов
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView.Columns.Count; j++) // Перебираем все столбцы
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                // Форматирование: сделать заголовки жирными и выровнять по центру
                Excel.Range headerRange = worksheet.Range["A1:E1"]; // Обновлено для 5 столбцов
                headerRange.Font.Bold = true;
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Автоматическая подгонка ширины столбцов
                worksheet.Columns.AutoFit();

                // Сохранение файла через диалог
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                    saveDialog.Title = "Сохранить таблицу в Excel";
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveDialog.FileName);
                        MessageBox.Show($"Таблица успешно экспортирована в {saveDialog.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Освобождение COM-объектов
                if (worksheet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                if (workbook != null)
                {
                    workbook.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                }
                if (excelApp != null)
                {
                    excelApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
                }
            }
        }

        public void ExportToTxt(DataGridView dataGridView, Pendulum pendulum)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста. Сначала выполните расчет.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
                saveDialog.Title = "Сохранить таблицу в TXT";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                        {
                            writer.WriteLine("Анализатор Маятника");
                            writer.WriteLine($"Длина нити: {pendulum.Length:F2} м");
                            writer.WriteLine($"Масса груза: {pendulum.Mass:F2} кг");
                            writer.WriteLine($"Начальный угол: {pendulum.InitialAngle:F2} рад");
                            writer.WriteLine($"Гравитация: {pendulum.Gravity:F2} м/с²");
                            writer.WriteLine($"Период: {pendulum.CalculatePeriod():F2} с");
                            writer.WriteLine($"Энергия: {pendulum.CalculateEnergy():F2} Дж");
                            writer.WriteLine();

                            // Заголовки для всех столбцов
                            writer.WriteLine("Время (с)\tУгол (рад)\tПотенц. энергия (Дж)\tКинет. энергия (Дж)\tОбщая энергия (Дж)");
                            writer.WriteLine("-------------------------------------------------------------");

                            // Заполнение данных для всех столбцов
                            for (int i = 0; i < dataGridView.Rows.Count; i++)
                            {
                                string time = dataGridView.Rows[i].Cells[0].Value?.ToString() ?? "";
                                string angle = dataGridView.Rows[i].Cells[1].Value?.ToString() ?? "";
                                string potentialEnergy = dataGridView.Rows[i].Cells[2].Value?.ToString() ?? "";
                                string kineticEnergy = dataGridView.Rows[i].Cells[3].Value?.ToString() ?? "";
                                string totalEnergy = dataGridView.Rows[i].Cells[4].Value?.ToString() ?? "";
                                writer.WriteLine($"{time}\t{angle}\t{potentialEnergy}\t{kineticEnergy}\t{totalEnergy}");
                            }
                        }
                        MessageBox.Show($"Таблица успешно сохранена в {saveDialog.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void ExportGraph(PictureBox graphBox)
        {
            if (!graphBox.Visible || graphBox.Tag == null)
            {
                MessageBox.Show("График не отображается. Сначала выполните расчет и выберите вид 'График'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PNG файлы (*.png)|*.png";
                saveDialog.Title = "Сохранить график";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Bitmap bitmap = new Bitmap(graphBox.Width, graphBox.Height))
                        {
                            graphBox.DrawToBitmap(bitmap, new Rectangle(0, 0, graphBox.Width, graphBox.Height));
                            bitmap.Save(saveDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        MessageBox.Show($"График успешно сохранён в {saveDialog.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}