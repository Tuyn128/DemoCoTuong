namespace ChineseChess.Properties {


    // Lớp này cho phép bạn xử lý các sự kiện cụ thể trên lớp cài đặt:
    // Sự kiện SettingChanging được kích hoạt trước khi giá trị của cài đặt được thay đổi.
    // Sự kiện PropertyChanged được kích hoạt sau khi giá trị của cài đặt được thay đổi.
    // Sự kiện Cài đặt được tải lên sau khi các giá trị cài đặt được tải.
    // Sự kiện SettingSaving được kích hoạt trước khi các giá trị cài đặt được lưu.
    internal sealed partial class Settings {
        
        public Settings() {
            // // To add event handlers for saving and changing settings, uncomment the lines below:
            //
            // this.SettingChanging += this.SettingChangingEventHandler;
            //
            // this.SettingsSaving += this.SettingsSavingEventHandler;
            //
        }
        
        private void SettingChangingEventHandler(object sender, System.Configuration.SettingChangingEventArgs e) {
            // Add code to handle the SettingChangingEvent event here.
        }
        
        private void SettingsSavingEventHandler(object sender, System.ComponentModel.CancelEventArgs e) {
            // Add code to handle the SettingsSaving event here.
        }
    }
}
