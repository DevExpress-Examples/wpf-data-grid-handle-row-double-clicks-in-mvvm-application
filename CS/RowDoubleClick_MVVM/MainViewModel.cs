using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace RowDoubleClick_MVVM {
    public class DataItem {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class MainViewModel : ViewModelBase {
        public ObservableCollection<DataItem> Items { get; }
        IMessageBoxService MessageBoxService { get { return GetService<IMessageBoxService>(); } }
        
        public MainViewModel() {
            Items = new ObservableCollection<DataItem>(GetItems());
        }
        IEnumerable<DataItem> GetItems() {
            return Enumerable.Range(0, 10).Select(i => new DataItem() { Id = i, Name = "item " + i });
        }

        [Command]
        public void RowDoubleClick(RowClickArgs args) {
            MessageBoxService.ShowMessage("Row double click: " + ((DataItem)args.Item).Name);
        }
    }
}
