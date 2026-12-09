using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using FlyGates.Infraestructure.Configuration;
using FlyGates.Infraestructure.Services.ProductImageReferences;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace FlyGates.Application.Tests;

public sealed class S3ProductImageReferenceStorageTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ListHandlesNullObjectsOnEmptyPages(bool hasPreviousPage)
    {
        using var services = new ServiceCollection()
            .Configure<AwsS3Options>(options => options.BucketName = "test-bucket")
            .BuildServiceProvider();
        using var client = new ListingClient(hasPreviousPage);
        var storage = new S3ProductImageReferenceStorage(client,
            services.GetRequiredService<IOptionsMonitor<AwsS3Options>>(),
            NullLogger<S3ProductImageReferenceStorage>.Instance);

        var objects = await storage.ListAsync(default);

        if (hasPreviousPage)
            Assert.Equal("images/123/photo.png", Assert.Single(objects).Key);
        else
            Assert.Empty(objects);
        Assert.Equal(hasPreviousPage ? 2 : 1, client.Requests.Count);
        Assert.All(client.Requests, request => Assert.Equal("product-image-references/", request.Prefix));
        if (hasPreviousPage)
            Assert.Equal("next-page", client.Requests[1].ContinuationToken);
    }

    private sealed class ListingClient(bool hasPreviousPage)
        : AmazonS3Client(new AnonymousAWSCredentials(), RegionEndpoint.USEast1)
    {
        public List<ListObjectsV2Request> Requests { get; } = [];

        public override Task<ListObjectsV2Response> ListObjectsV2Async(
            ListObjectsV2Request request, CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            return Task.FromResult(hasPreviousPage && Requests.Count == 1
                ? new ListObjectsV2Response
                {
                    S3Objects =
                    [
                        new S3Object
                        {
                            Key = "product-image-references/images/123/photo.png",
                            Size = 10,
                            LastModified = DateTime.UtcNow,
                        },
                    ],
                    IsTruncated = true,
                    NextContinuationToken = "next-page",
                }
                : new ListObjectsV2Response { S3Objects = null, IsTruncated = false });
        }
    }
}
