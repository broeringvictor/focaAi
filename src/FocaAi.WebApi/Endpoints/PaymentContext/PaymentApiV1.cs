namespace FocaAi.WebApi.Endpoints.PaymentContext;

public static class PaymentApiV1
{
    public static IEndpointRouteBuilder MapPaymentApiV1(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/v1/payment");
        
        
        var ordersGroup = group.MapGroup("/orders").WithTags("Payment - Orders").RequireAuthorization();
        Orders.PaymentApiV1.MapCreateOrder(ordersGroup);
        
        var voucherGroup = group.MapGroup("/voucher").WithTags("Payment - Voucher").RequireAuthorization();
        Vouncher.PaymentApiV1.MapCreateVoucher(voucherGroup);
        return routes;
    }
}