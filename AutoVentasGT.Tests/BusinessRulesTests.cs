using AutoVentasGT.Web.Services;
using Xunit;

namespace AutoVentasGT.Tests;

public class BusinessRulesTests
{
    [Fact] public void Quote_Emitida_CanGoToSeguimiento() => Assert.True(BusinessRules.CanChangeQuote("Emitida", "Seguimiento"));
    [Fact] public void Quote_Emitida_CanBeRejected() => Assert.True(BusinessRules.CanChangeQuote("Emitida", "Rechazada"));
    [Fact] public void Quote_Rechazada_CannotChange() => Assert.False(BusinessRules.CanChangeQuote("Rechazada", "Seguimiento"));
    [Fact] public void Quote_Aceptada_CannotChange() => Assert.False(BusinessRules.CanChangeQuote("Aceptada", "Rechazada"));
    [Fact] public void Sale_RequiresAvailability() => Assert.False(BusinessRules.CanConfirmSale("Emitida", 1, "Vendido", false));
    [Fact] public void Sale_CannotBeDuplicated() => Assert.False(BusinessRules.CanConfirmSale("Emitida", 1, "Disponible", true));
    [Fact] public void Sale_ValidConditions() => Assert.True(BusinessRules.CanConfirmSale("Emitida", 1, "Disponible", false));
    [Fact] public void Sale_RequiresOneLine() => Assert.False(BusinessRules.CanConfirmSale("Emitida", 0, "Disponible", false));
    [Fact] public void SoldVehicle_CannotBeReactivated() => Assert.False(BusinessRules.CanSetVehicleStatus(true, "Disponible"));
    [Fact] public void SoldVehicle_CanRemainSold() => Assert.True(BusinessRules.CanSetVehicleStatus(true, "Vendido"));
    [Fact] public void Total_SumsLines() => Assert.Equal(220000m, BusinessRules.CalculateTotal([100000m, 120000m]));
    [Fact] public void Category_RejectsUnknownValue() => Assert.False(BusinessRules.IsAllowedCategory("Inexistente"));
    [Fact] public void Stage_AcceptsNegotiation() => Assert.True(BusinessRules.IsAllowedStage("Negociación"));
}
