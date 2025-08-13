using AccountSoftware.Data;
using AccountSoftware.Interface;
using AccountSoftware.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using System;

namespace AccountSoftware.Service
{
    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;
        private readonly MLContext _mlContext;
        private ITransformer _model;

        public SaleService(ApplicationDbContext context)
        {
            _context = context;
            _mlContext = new MLContext();
        }

        public async Task TrainSalesForecastModelAsync(int productId)
        {
            // Load historical sales data for the specified product
            var sales = await _context.SaleItems
                .Where(si => si.ProductId == productId)
                .Select(si => new SaleForecastInput
                {
                    DayOfYear = si.Sale.SaleDate.DayOfYear,
                    Year = si.Sale.SaleDate.Year,
                    Quantity = si.Quantity
                })
                .OrderBy(si => si.Year)
                .ThenBy(si => si.DayOfYear)
                .ToListAsync();

            // Validate data count (trainSize must be > 2 * windowSize)
            int minDataPoints = 15; // For default windowSize = 7, need at least 15 records
            if (sales.Count < minDataPoints)
            {
                throw new InvalidOperationException($"Insufficient sales data for product ID {productId}. At least {minDataPoints} sales records are required for forecasting.");
            }

            // Create data view
            var dataView = _mlContext.Data.LoadFromEnumerable(sales);

            // Define SSA forecasting pipeline
            int windowSize = 7; // Default: analyze weekly patterns
            int seriesLength = Math.Min(sales.Count, 30); // Use up to 30 days of data
            if (sales.Count <= 2 * windowSize)
            {
                windowSize = Math.Max(2, (sales.Count - 1) / 2); // Ensure trainSize > 2 * windowSize
                seriesLength = sales.Count; // Use all available data
            }

            var pipeline = _mlContext.Forecasting.ForecastBySsa(
                outputColumnName: nameof(SaleForecastOutput.ForecastedQuantity),
                inputColumnName: nameof(SaleForecastInput.Quantity),
                windowSize: windowSize,
                seriesLength: seriesLength,
                trainSize: sales.Count,
                horizon: 7,
                confidenceLevel: 0.95f,
                confidenceLowerBoundColumn: "LowerBoundQuantity",
                confidenceUpperBoundColumn: "UpperBoundQuantity");

            // Train model
            _model = pipeline.Fit(dataView);

            // Save model to disk
            _mlContext.Model.Save(_model, dataView.Schema, $"SalesForecastModel_{productId}.zip");
        }

        public async Task<float[]> ForecastSalesAsync(int productId, DateTime startDate, int horizon)
        {
            try
            {
                if (_model == null)
                {
                    // Check if a saved model exists
                    string modelPath = $"SalesForecastModel_{productId}.zip";
                    if (System.IO.File.Exists(modelPath))
                    {
                        try
                        {
                            _model = _mlContext.Model.Load(modelPath, out var schema);
                        }
                        catch (Exception ex)
                        {
                            throw new InvalidOperationException($"Failed to load model for product ID {productId}: {ex.Message}");
                        }
                    }
                    else
                    {
                        await TrainSalesForecastModelAsync(productId);
                    }
                }

                // Create time series prediction engine
                var forecastingEngine = _model.CreateTimeSeriesEngine<SaleForecastInput, SaleForecastOutput>(_mlContext);

                // Generate forecast
                var forecast = forecastingEngine.Predict(horizon);
                return forecast.ForecastedQuantity; // Returns float[]
            }
            catch (InvalidOperationException ex)
            {
                throw; // Rethrow user-friendly exceptions
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error generating forecast for product ID {productId}: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Sale>> GetSalesAsync()
        {
            return await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .ToListAsync();
        }
    }
}
