using MCP.Helpers;
using MCP.Models;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCP.Tools
{
    [McpServerToolType]
    public class SampleTool
    {
        /// <summary>
        /// Sample tool
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [McpServerTool, Description("Add Tool Description.")]
        public async Task<BaseClassDTO<object>> GetBaseDTOSample([Description("Add parameters description ")] object req) // Use dto instead of object
        {
            var response = new BaseClassDTO<object>();
            try
            {
                return response;
            }
            catch(Exception ex)
            {
                response.Success = false;
                response.Message = "Server side error occured.";
                response.Result = null;
                return response;
            }

        }
    }
}
