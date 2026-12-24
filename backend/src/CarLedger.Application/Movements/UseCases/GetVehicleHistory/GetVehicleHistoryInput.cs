namespace CarLedger.Application.Movements.UseCases.GetVehicleHistory;

public record GetVehicleHistoryInput(HistoryFilter Filter, int Page, int PageSize);
