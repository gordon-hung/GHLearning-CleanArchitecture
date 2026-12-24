using CorrelationId;

using CorrelationId.Abstractions;
using GHLearning.CleanArchitectureSample.SharedKernel;
using Microsoft.AspNetCore.Http;

namespace GHLearning.CleanArchitectureSample.Infrastructure.Correlations;

internal sealed class CustomCorrelationIdProvider(ISequentialGuidGenerator sequentialGuidGenerator) : ICorrelationIdProvider
{
	public string GenerateCorrelationId(HttpContext context)
		=> context.Request.Headers[CorrelationIdOptions.DefaultHeader].FirstOrDefault()
		?? context.Items[CorrelationIdOptions.DefaultHeader]?.ToString()
		?? sequentialGuidGenerator.NewId().ToString();
}