using Vibify.Common.Tests.Features.DataAttributes.DateTimeOffsets.Empty;

namespace Vibify.Posts.Tests.Features.Users.DataAttributes.UpdatedAtUtc;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserUpdatedAtUtcEmptyWithMessageDataAttribute : EmptyDateTimeOffsetWithMessageDataAttribute;
