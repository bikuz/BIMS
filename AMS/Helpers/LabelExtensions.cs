using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace AMS.Helpers
{
    public static class LabelExtensions

    {
        //public static MvcHtmlString Label(this HtmlHelper html, string expression, string labelText = "")
        //{
        //    return LabelHelper(html, ModelMetadata.FromStringExpression(expression, html.ViewData), expression, labelText);
        //}

        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText, object htmlAttributes)
        {
            return LabelHelper(html, ModelMetadata.FromLambdaExpression(expression, html.ViewData), ExpressionHelper.GetExpressionText(expression), labelText, new RouteValueDictionary(htmlAttributes));
        }

        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, IDictionary<string, object> htmlAttributes)
        {
            return LabelHelper(html, ModelMetadata.FromLambdaExpression(expression, html.ViewData), ExpressionHelper.GetExpressionText(expression), "", htmlAttributes);
        }

        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes)
        {
            return LabelHelper(html, ModelMetadata.FromLambdaExpression(expression, html.ViewData), ExpressionHelper.GetExpressionText(expression), "", new RouteValueDictionary(htmlAttributes));
        }

        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText)
        {
            return LabelHelper(html, ModelMetadata.FromLambdaExpression(expression, html.ViewData), ExpressionHelper.GetExpressionText(expression), labelText, new RouteValueDictionary());
        }

        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression)
        {
            return LabelHelper(html, ModelMetadata.FromLambdaExpression(expression, html.ViewData), ExpressionHelper.GetExpressionText(expression), "", new RouteValueDictionary());
        }

        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "This is an appropriate nesting of generic types")]
        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText, IDictionary<string, object> htmlAttributes)
        {

            return LabelHelper(html,

                ModelMetadata.FromLambdaExpression(expression, html.ViewData),

                ExpressionHelper.GetExpressionText(expression), labelText, htmlAttributes);

        }



        private static MvcHtmlString LabelHelper(HtmlHelper html,
            ModelMetadata metadata, string htmlFieldName, string labelText, IDictionary<string, object> htmlAttributes)

        {

            if (string.IsNullOrEmpty(labelText))

            {

                labelText = metadata.DisplayName ?? metadata.PropertyName ?? htmlFieldName.Split('.').Last();

            }



            if (string.IsNullOrEmpty(labelText))

            {

                return MvcHtmlString.Empty;

            }



            bool isRequired = false;



            if (metadata.ContainerType != null)

            {

                isRequired = metadata.ContainerType.GetProperty(metadata.PropertyName)

                                .GetCustomAttributes(typeof(RequiredAttribute), false)

                                .Length == 1;

            }



            TagBuilder tag = new TagBuilder("label");

            tag.Attributes.Add(

                "for",

                TagBuilder.CreateSanitizedId(

                    html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(htmlFieldName)

                )

            );

            foreach (var item in htmlAttributes)
            {
                tag.Attributes.Add(item.Key, item.Value.ToString());
            }


            if (isRequired)
            {
                tag.InnerHtml = labelText + "<span style='color:red;'> *</span>";
            }
            else
                tag.SetInnerText(labelText);

            var output = tag.ToString(TagRenderMode.Normal);


            return MvcHtmlString.Create(output);

        }

    }
}