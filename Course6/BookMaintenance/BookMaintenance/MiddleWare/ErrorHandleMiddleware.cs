namespace BookMaintenance.MiddleWare
{
    public class ErrorHandleMiddleware
    {
        private readonly RequestDelegate _next;
        public ErrorHandleMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // 轉發請求
            }
            catch (Exception ex)
            {
                BookMaintenance.Common.Logger.Write(ex.ToString(), Common.Logger.LogCategoryEnum.Error);
                context.Response.StatusCode = 500;
                context.Response.Redirect("/Home/Error");
            }
        }
    }
}

