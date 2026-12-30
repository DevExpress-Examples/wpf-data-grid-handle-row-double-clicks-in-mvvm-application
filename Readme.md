<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/128650706/24.2.1%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/E2458)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->

# WPF Data Grid - How to Handle Row Double-clicks in an MVVM Application

This example demonstrates how to process double-clicks in a View Model if you want to maintain a clean MVVM pattern.

Create a command and bind it to the [RowDoubleClickCommand](https://docs.devexpress.com/WPF/DevExpress.Xpf.Grid.TableView.RowDoubleClickCommand) property. The View Model uses [DXMessageBoxService](https://docs.devexpress.com/WPF/17415/mvvm-framework/services/predefined-set/message-box-services/dxmessageboxservice) to display a message box.

<!-- default file list -->

## Files to Look At

* [MainWindow.xaml](./CS/RowDoubleClick_MVVM/MainWindow.xaml) ([MainWindow.xaml](./VB/RowDoubleClick_MVVM/MainWindow.xaml))
* [MainViewModel.cs](./CS/RowDoubleClick_MVVM/MainViewModel.cs#L25-L28) ([MainViewModel.vb](./VB/RowDoubleClick_MVVM/MainViewModel.vb#L31-L34))

<!-- default file list end -->

## Documentation

- [TableView.RowDoubleClickCommand](https://docs.devexpress.com/WPF/DevExpress.Xpf.Grid.TableView.RowDoubleClickCommand)
- [TreeListView.RowDoubleClickCommand](https://docs.devexpress.com/WPF/DevExpress.Xpf.Grid.TreeListView.RowDoubleClickCommand)

## More Examples

- [How to Handle Row Double-clicks](https://github.com/DevExpress-Examples/how-to-handle-row-double-clicks-e2915)
<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=wpf-data-grid-handle-row-double-clicks-in-mvvm-application&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=wpf-data-grid-handle-row-double-clicks-in-mvvm-application&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
