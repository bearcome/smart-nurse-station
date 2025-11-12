using System.Text.Json;
using BootstrapBlazorApp.Lib.IServices;
using BootstrapBlazorApp.Lib.Options;

namespace BootstrapBlazorApp.Lib.Components.Base;

public abstract class BaseComponent : ComponentBase
{
    [Inject, NotNull]
    protected ISpeechService? SpeechService { get; set; }


    [Inject, NotNull]
    protected HttpService? HttpService { get; set; }

    [Inject, NotNull]
    protected JsonSerializerOptions? JsonSerializerOptions { get; set; }

    [Inject, NotNull]
    protected DialogService? DialogService { get; set; }

    [Inject, NotNull]
    protected ToastService? ToastService { get; set; }

    [Inject, NotNull]
    protected TitleService? TitleService { get; set; }


    [Inject, NotNull]
    protected PageOptions? PageOptions { get; set; }

    [NotNull]
    protected IEnumerable<int> PageItemsSource => PageOptions.PageItemsSource;


    protected async Task ToastSuccess() => await ToastService.Success("操作成功", "操作成功");
    protected async Task ToastFail() => await ToastService.Error("操作失败", "操作失败");


    protected async Task AutoAlarm(string content)
    {

        await SpeechService.Play(content);
    }

    protected async Task<T?> GetFromJsonRetNullableAsync<T>(string url)
    {
        var res = await HttpService.GetFromJsonAsync<T>(url);

        if (res == null)
        {
            await ToastSuccess();
        }

        return res;

    }
    protected async Task<T?> GetFromJsonAsync<T>(string url)
    {
        var res = await HttpService.GetFromJsonAsync<T>(url);
        if (res == null)
        {
            await ToastFail();
        }

        return res;
    }

    protected async Task<bool> PostAsJsonAsync<T>(string url, T obj)
    {
        var res = await HttpService.PostAsJsonAsync<T>(url, obj);

        if (res)
        {
            await ToastSuccess();
        }
        else
        {
            await ToastFail();
        }
        return res;
    }

    protected async Task<bool> PutAsJsonAsync<T>(string url, T obj)
    {
        var res = await HttpService.PutAsJsonAsync<T>(url, obj);
        if (res)
        {
            await ToastSuccess();
        }
        else
        {
            await ToastFail();
        }
        return res;

    }

    protected async Task<bool> DeleteAsync(string url)
    {
        var res = await HttpService.DeleteAsync(url);
        if (res)
        {
            await ToastSuccess();
        }
        else
        {
            await ToastFail();
        }
        return res;

    }

    protected async Task<QueryData<TView>> OnQueryAsync<TView, TQuery>(string url, TQuery query, QueryPageOptions options) where TView : class, new() where TQuery : ISearchModel, new()
    {
        return await HttpService.OnQueryAsync<TView, TQuery>(url, query, options);
    }
    protected async Task<QueryData<TView>> OnQueryListAsync<TView>(string url, QueryPageOptions options) where TView : class, new()
    {
        return await HttpService.OnQueryListAsync<TView>(url, options);
    }

}