using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;

namespace myProjectStartCore.AppsCore
{
    // Serve per gestire più pulsanti Submit nella stessa form.
    // Aggiungere al <button type="submit" name="Request:AddFiles" ....
    // Nel controller impostare l'attributo
    // [MultipleButton(Name="Request", Argument ="AddFiles")]

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class MultipleButtonAttribute : ActionMethodSelectorAttribute
    {
        public string Name { get; set; } = "";
        public string Argument { get; set; } = "";

        public override bool IsValidForRequest(RouteContext routeContext, ActionDescriptor action)
        {
            var keyValue = $"{Name}:{Argument}";
            var value = routeContext.HttpContext.Request.Form[keyValue];
            return !string.IsNullOrEmpty(value);
        }
    }
}
