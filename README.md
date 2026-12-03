# OpenAPI Linter with API Center (Azure)

[API Analysis - Microsoft managed (API Center)](https://learn.microsoft.com/en-us/azure/api-center/enable-managed-api-analysis-linting)
[API Analysis - self managed (API Center)](https://learn.microsoft.com/en-us/azure/api-center/enable-api-analysis-linting)


### API Analysis within API Center:
- Self-managed means deploying and maintaining a service that runs Spectral—not implementing Spectral itself.
- Building our own linting service may conflict with Robert’s restriction on retaining APIE’s concept. That needs clarification before recommending it.

### Summary:
Azure API Center offers self-managed and Microsoft-managed API analysis.

The self-managed option requires us to deploy and maintain a Spectral-based linting service.

The Microsoft-managed option removes the need to maintain the linting engine. However, it analyzes API definitions uploaded to API Center, and Microsoft documents a completion time ranging from a few minutes to 24 hours.