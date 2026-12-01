using Application.ApiContracts.Output.Responses;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Outputs.Queries.GetReturnableOutputById;

public sealed record GetReturnableOutputByIdQuery(int Id) : IRequest<Result<OrderDetailResponse>>;
