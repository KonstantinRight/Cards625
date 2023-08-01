using System;
using System.Reflection;
using System.Windows.Input;
using System.Linq.Expressions;
using System.Collections.Generic;
using ReactiveUI;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Services;
public class BindingService
{
    public BindingService()
    {
        CtrlQCommand = CreateCommand(x => x.CtrlQCommand);
        CtrlWCommand = CreateCommand(x => x.CtrlWCommand);
        CtrlECommand = CreateCommand(x => x.CtrlECommand);
        CtrlCCommand = CreateCommand(x => x.CtrlCCommand);
        EscCommand = CreateCommand(x => x.EscCommand);
        SpaceCommand = CreateCommand(x => x.SpaceCommand);
        ArUpCommand = CreateCommand(x => x.ArUpCommand);
        ArDownCommand = CreateCommand(x => x.ArDownCommand);
        ArLeftCommand = CreateCommand(x => x.ArLeftCommand);
        ArRightCommand = CreateCommand(x => x.ArRightCommand);
    }
    public void Accept(ExplorerViewModel explorer)
    {
        commands = new();
        SetCommand(x => CtrlQCommand, explorer.AddCategoryCommand);
        SetCommand(x => CtrlWCommand, explorer.AddCardOnlineCommand);
        SetCommand(x => CtrlECommand, explorer.AddCardOnlineCommand);

        SetCommand(x => EscCommand, explorer.CloseCommand);
        SetCommand(x => SpaceCommand, explorer.SwitchNameStateCommand);
        SetCommand(x => CtrlCCommand, explorer.ClipboardCopyCommand);

        SetCommand(x => ArUpCommand, explorer.PreviousCategoryCommand);
        SetCommand(x => ArDownCommand, explorer.NextCategoryCommand);
        SetCommand(x => ArLeftCommand, explorer.PreviousImageCommand);
        SetCommand(x => ArRightCommand, explorer.NextImageCommand);
    }
    public void Accept(CardViewModel card)
    {
        commands = new();
        SetCommand(x => x.ArLeftCommand, card.PreviousCardCommand);
        SetCommand(x => x.ArRightCommand, card.NextCardCommand);
        SetCommand(x => EscCommand, card.CloseCommand);
        SetCommand(x => SpaceCommand, card.SwitchShowNameCommand);
        SetCommand(x => CtrlCCommand, card.ClipboardCopyCommand);
    }
    public ICommand CtrlQCommand { get; }
    public ICommand CtrlWCommand { get; }
    public ICommand CtrlECommand { get; }
    public ICommand CtrlCCommand { get; }
    public ICommand EscCommand { get; }
    public ICommand SpaceCommand { get; }
    public ICommand ArUpCommand { get; }
    public ICommand ArDownCommand { get; }
    public ICommand ArLeftCommand { get; }
    public ICommand ArRightCommand { get; }

    private Dictionary<string, ICommand> commands = new();
    private ICommand CreateCommand(string property)
        => ReactiveCommand.Create(() =>
        {
            GetCommand(property).Execute(null);
        });
    private ICommand CreateCommand(Expression<Func<BindingService, ICommand>> property)
        => CreateCommand(GetPropertyInfo(property).Name);
    private ICommand GetCommand(string property)
    {
        if (!commands.TryGetValue(property, out var result))
        {
            result = ReactiveCommand.Create(() => { });
            commands.Add(property, result);
        }    
        return result;
    }
    private void SetCommand(string property, ICommand command)
    {
        commands.Add(property, command);
    }
    private void SetCommand(Expression<Func<BindingService, ICommand>> property, ICommand command)
        => SetCommand(GetPropertyInfo(property).Name, command);

    private static PropertyInfo GetPropertyInfo<TSource, TProperty>(Expression<Func<TSource, TProperty>> propertyLambda)
        => propertyLambda.Body is MemberExpression member && member.Member is PropertyInfo propInfo
            ? propInfo
            : throw new ArgumentException("Wrong property argument");
}
