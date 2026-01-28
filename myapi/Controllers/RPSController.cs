using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myapi.Services;
using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers;

    [ApiController]
    [Route("[controller]")]
    public class RPSController : ControllerBase
    {
        private readonly IService _service;


        public RPSController(IService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route ("ComputerRnd")]

    public string ComputerRndSelection()
    {
        return _service.ComputerRnd();
    }




    }
