using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myapi.Services
{
    public class IService
    {
        public string ComputerRnd()
        {
            Random computerSelection = new Random();
            string[] gameSelection = ["rock", "paper", "scissors"];
            return gameSelection[computerSelection.Next(0,3)];
        }
    }
}