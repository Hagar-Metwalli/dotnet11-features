using System.ComponentModel.DataAnnotations;

namespace Payments.Api.Contracts;

public sealed record PayOrderRequest([Required] string CardToken);
