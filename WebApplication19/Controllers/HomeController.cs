using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication19.Models;
using WebApplication19.ViewModels;

namespace WebApplication19.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new MatrixViewModel
            {
                MatrixSize = 3,
                FirstMatrix = new int[3, 3],
                SecondMatrix = new int[3, 3],
                ResultMatrix = new int[3, 3]
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(MatrixViewModel model, string operation)
        {
            if(string.IsNullOrEmpty(operation))
            {
                model.FirstMatrix = new int[model.MatrixSize, model.MatrixSize];
                model.SecondMatrix = new int[model.MatrixSize, model.MatrixSize];
                return View(model);
            }

            model.FirstMatrix = new int[model.MatrixSize, model.MatrixSize];
            model.SecondMatrix = new int[model.MatrixSize, model.MatrixSize];
            model.ResultMatrix = new int[model.MatrixSize, model.MatrixSize];

            for( int i = 0; i < model.MatrixSize; i++)
            {
                for( int j = 0; j < model.MatrixSize; j++)
                {
                    model.FirstMatrix[i, j] = int.Parse(Request.Form[$"FirstMatrix[{i}][{j}]"]);
                    model.SecondMatrix[i, j] = int.Parse(Request.Form[$"SecondMatrix[{i}][{j}]"]);
                }
            }

            if(operation == "Add")
            {
                for(int i = 0; i < model.MatrixSize; i++)
                {
                    for (int j = 0; j < model.MatrixSize; j++)
                    {
                        model.ResultMatrix[i, j] = model.FirstMatrix[i, j] + model.SecondMatrix[i, j];
                    }
                }
            }
            else if(operation == "Multiply")
            {
                for(int i = 0; i <model.MatrixSize; i++)
                {
                    for (int j = 0; j < model.MatrixSize; j++)
                    {
                        model.ResultMatrix[i, j] = 0;
                        for(int k = 0; k < model.MatrixSize; k++)
                        {
                            model.ResultMatrix[i, j] += model.FirstMatrix[i, k] * model.SecondMatrix[k, j];
                        }
                    }
                }
            }

            return View(model);

        }

        
    }
}
