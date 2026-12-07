using AutoServicePro.Application.DTOs;
using AutoServicePro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoServicePro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WorkOrdersController(IWorkOrderService workOrderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<WorkOrderResponseDto>> Create([FromBody] CreateWorkOrderDto dto)
    {
        var result = await workOrderService.CreateWorkOrderAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetAll()
    {
        return Ok(await workOrderService.GetAllWorkOrdersAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderResponseDto>> GetById(int id)
    {
        return Ok(await workOrderService.GetWorkOrderByIdAsync(id));
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<ActionResult<WorkOrderResponseDto>> Complete(int id)
    {
        return Ok(await workOrderService.CompleteWorkOrderAsync(id));
    }
}
