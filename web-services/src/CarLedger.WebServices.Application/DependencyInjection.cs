using CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.DeleteAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;
using CarLedger.WebServices.Application.Catalog.UseCases.ListCities;
using CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;
using CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;
using CarLedger.WebServices.Application.Catalog.UseCases.ListModels;
using CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;
using CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;
using CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;
using CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;
using CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;
using CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;
using CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;
using CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;
using CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;
using CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;
using CarLedger.WebServices.Application.Incomes.UseCases.DeleteIncome;
using CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;
using CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;
using CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;
using CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;
using CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;
using CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;
using CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;
using CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;
using CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;
using CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;
using CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.WebServices.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IGetCurrentUserUseCase, GetCurrentUserUseCase>();
        services.AddScoped<IUpdateCurrentUserUseCase, UpdateCurrentUserUseCase>();
        services.AddScoped<IListMakesUseCase, ListMakesUseCase>();
        services.AddScoped<IListModelsUseCase, ListModelsUseCase>();
        services.AddScoped<IListTrimsUseCase, ListTrimsUseCase>();
        services.AddScoped<IListVehicleClassesUseCase, ListVehicleClassesUseCase>();
        services.AddScoped<IListServiceTypesUseCase, ListServiceTypesUseCase>();
        services.AddScoped<IListCitiesUseCase, ListCitiesUseCase>();
        services.AddScoped<IListExpenseCategoriesUseCase, ListExpenseCategoriesUseCase>();
        services.AddScoped<IVehiclePeriodSummaryCalculator, VehiclePeriodSummaryCalculator>();
        services.AddScoped<IListVehiclesUseCase, ListVehiclesUseCase>();
        services.AddScoped<ICreateVehicleUseCase, CreateVehicleUseCase>();
        services.AddScoped<IGetVehicleUseCase, GetVehicleUseCase>();
        services.AddScoped<IGetVehicleSummaryUseCase, GetVehicleSummaryUseCase>();
        services.AddScoped<IUpdateVehicleUseCase, UpdateVehicleUseCase>();
        services.AddScoped<IDeleteVehicleUseCase, DeleteVehicleUseCase>();
        services.AddScoped<IListVehicleActivitiesUseCase, ListVehicleActivitiesUseCase>();
        services.AddScoped<IChangeVehicleActivityUseCase, ChangeVehicleActivityUseCase>();
        services.AddScoped<IListVehicleExpensesUseCase, ListVehicleExpensesUseCase>();
        services.AddScoped<ICreateExpenseUseCase, CreateExpenseUseCase>();
        services.AddScoped<IUpdateExpenseUseCase, UpdateExpenseUseCase>();
        services.AddScoped<IDeleteExpenseUseCase, DeleteExpenseUseCase>();
        services.AddScoped<IListVehicleFuelLogsUseCase, ListVehicleFuelLogsUseCase>();
        services.AddScoped<ICreateFuelLogUseCase, CreateFuelLogUseCase>();
        services.AddScoped<IListVehicleIncomesUseCase, ListVehicleIncomesUseCase>();
        services.AddScoped<ICreateIncomeUseCase, CreateIncomeUseCase>();
        services.AddScoped<IUpdateIncomeUseCase, UpdateIncomeUseCase>();
        services.AddScoped<IDeleteIncomeUseCase, DeleteIncomeUseCase>();
        services.AddScoped<IListVehicleRemindersUseCase, ListVehicleRemindersUseCase>();
        services.AddScoped<ICreateReminderUseCase, CreateReminderUseCase>();
        services.AddScoped<IUpdateReminderUseCase, UpdateReminderUseCase>();
        services.AddScoped<IListVehicleRecurringCostsUseCase, ListVehicleRecurringCostsUseCase>();
        services.AddScoped<ICreateRecurringCostUseCase, CreateRecurringCostUseCase>();
        services.AddScoped<IUpdateRecurringCostUseCase, UpdateRecurringCostUseCase>();
        services.AddScoped<ICreateAttachmentUseCase, CreateAttachmentUseCase>();
        services.AddScoped<IGetAttachmentUseCase, GetAttachmentUseCase>();
        services.AddScoped<IDeleteAttachmentUseCase, DeleteAttachmentUseCase>();
        services.AddScoped<IGetAttachmentContentUseCase, GetAttachmentContentUseCase>();
        return services;
    }
}
