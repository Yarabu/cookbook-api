using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Tags.Commands;
using Domain.Tags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("tags")]
[ApiController]
public class TagsController(ISender sender, ITagQueries tagQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(CancellationToken cancellationToken)
    {
        var tags = await tagQueries.GetAll(cancellationToken);

        return tags.Select(TagDto.FromDomainModel).ToList();
    }
    
    [HttpGet("{tagId:guid}")]
    public async Task<ActionResult<TagDto>> Get(
        [FromRoute] Guid tagId,
        CancellationToken cancellationToken)
    {
        var tag = await tagQueries.GetById(new TagId(tagId), cancellationToken);

        return tag.Match<ActionResult<TagDto>>(
            t => TagDto.FromDomainModel(t),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<TagDto>> Create(
        [FromBody] CreateTagDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateTagCommand { Name = request.Name };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TagDto>>(
            tag => CreatedAtAction(nameof(Get), new { tagId = tag.Id.Value }, TagDto.FromDomainModel(tag)),
            error => error.ToObjectResult());
    }
}