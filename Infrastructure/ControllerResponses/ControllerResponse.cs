using System;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Infrastructure.ControllerResponses;

public abstract class ControllerResponse
{
    private readonly Action<Controller>? _configureController;

    protected ControllerResponse(Action<Controller>? configureController)
    {
        _configureController = configureController;
    }

    public IActionResult BuildResult(Controller controller)
    {
        _configureController?.Invoke(controller);
        return Execute(controller);
    }

    protected abstract IActionResult Execute(Controller controller);

    public static ControllerResponse View(string? viewName = null, object? model = null, Action<Controller>? configure = null)
        => new ViewResponse(viewName, model, configure);

    public static ControllerResponse RedirectToAction(string action, string? controllerName = null, object? routeValues = null, Action<Controller>? configure = null)
        => new RedirectToActionResponse(action, controllerName, routeValues, configure);

    public static ControllerResponse Redirect(string url, Action<Controller>? configure = null)
        => new RedirectResponse(url, configure);

    public static ControllerResponse Json(object value, Action<Controller>? configure = null)
        => new JsonResponse(value, configure);

    public static ControllerResponse NotFound(Action<Controller>? configure = null)
        => new StatusCodeResponse(404, null, configure);

    public static ControllerResponse StatusCode(int statusCode, object? value = null, Action<Controller>? configure = null)
        => new StatusCodeResponse(statusCode, value, configure);

    private sealed class ViewResponse : ControllerResponse
    {
        private readonly string? _viewName;
        private readonly object? _model;

        public ViewResponse(string? viewName, object? model, Action<Controller>? configure)
            : base(configure)
        {
            _viewName = viewName;
            _model = model;
        }

        protected override IActionResult Execute(Controller controller)
            => controller.View(_viewName, _model);
    }

    private sealed class RedirectToActionResponse : ControllerResponse
    {
        private readonly string _action;
        private readonly string? _controller;
        private readonly object? _routeValues;

        public RedirectToActionResponse(string action, string? controllerName, object? routeValues, Action<Controller>? configure)
            : base(configure)
        {
            _action = action;
            _controller = controllerName;
            _routeValues = routeValues;
        }

        protected override IActionResult Execute(Controller controller)
            => controller.RedirectToAction(_action, _controller, _routeValues);
    }

    private sealed class RedirectResponse : ControllerResponse
    {
        private readonly string _url;

        public RedirectResponse(string url, Action<Controller>? configure)
            : base(configure)
        {
            _url = url;
        }

        protected override IActionResult Execute(Controller controller)
            => controller.Redirect(_url);
    }

    private sealed class JsonResponse : ControllerResponse
    {
        private readonly object _value;

        public JsonResponse(object value, Action<Controller>? configure)
            : base(configure)
        {
            _value = value;
        }

        protected override IActionResult Execute(Controller controller)
            => new JsonResult(_value);
    }

    private sealed class StatusCodeResponse : ControllerResponse
    {
        private readonly int _statusCode;
        private readonly object? _value;

        public StatusCodeResponse(int statusCode, object? value, Action<Controller>? configure)
            : base(configure)
        {
            _statusCode = statusCode;
            _value = value;
        }

        protected override IActionResult Execute(Controller controller)
        {
            return _value is null
                ? controller.StatusCode(_statusCode)
                : controller.StatusCode(_statusCode, _value);
        }
    }
}

public static class ControllerResponseExtensions
{
    public static IActionResult ToActionResult(this ControllerResponse response, Controller controller)
        => response.BuildResult(controller);
}
