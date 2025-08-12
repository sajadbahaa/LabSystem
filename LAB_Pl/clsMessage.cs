using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

public static class clsMessage
{

    public static DialogResult ShowConfirmation(this Form form, ConfirmationType confirmationType)
    {
        string message = string.Empty;
        string title = "تأكيد";
        MessageBoxIcon icon = MessageBoxIcon.Question;
        MessageBoxButtons buttons = MessageBoxButtons.YesNo;

        switch (confirmationType)
        {
            case ConfirmationType.ConfirmDelete:
                message = "هل أنت متأكد من عملية الحذف؟";
                title = "تأكيد الحذف";
                break;

            case ConfirmationType.ConfirmSave:
                message = "هل تريد حفظ البيانات؟";
                title = "تأكيد الحفظ";
                break;

            case ConfirmationType.ConfirmUpdate:
                message = "هل تريد حفظ التعديلات؟";
                title = "تأكيد التعديل";
                break;
        }

        return XtraMessageBox.Show(message, title, buttons, icon);
    }

    public static DialogResult ShowConfirmation(this Form form, string Message)
    {
        string message = Message;
        string title = "تأكيد";
        MessageBoxIcon icon = MessageBoxIcon.Question;
        MessageBoxButtons buttons = MessageBoxButtons.YesNo;
        return XtraMessageBox.Show(message, title, buttons, icon);
    }

    public static void DontHavePermission(this Form form)
    {
        string message = "ليس لديك الصلاحية المطلوبة";
        string title = "خطأ";
        XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    public static void ShowException(this Form form, Exception ex)
    {
        string message = $"حدث خطأ غير متوقع:\n{ex.Message}";
        string title = "خطأ";

        XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void ShowNotification(this Form form, MessageType messageType)
    {
        string message = string.Empty;
        string title = "الرسالة";
        MessageBoxIcon icon = MessageBoxIcon.Information;
        MessageBoxButtons buttons = MessageBoxButtons.OK;

        switch (messageType)
        {
            case MessageType.Save:
                message = "تم الحفظ بنجاح";
                title = "نجاح";
                icon = MessageBoxIcon.Information;
                break;

            case MessageType.Update:
                message = "تم التعديل بنجاح";
                title = "نجاح";
                icon = MessageBoxIcon.Information;
                break;

            case MessageType.Delete:
                message = "تم الحذف بنجاح";
                title = "نجاح";
                icon = MessageBoxIcon.Information;
                break;

            case MessageType.Error:
                message = "حدث خطأ أثناء تنفيذ العملية";
                title = "خطأ";
                icon = MessageBoxIcon.Error;
                break;


            case MessageType.ChoiceElement:
                message = "الرجاء قم باختيار العنصر اولا";
                title = "خطأ";
                icon = MessageBoxIcon.Error;
                break;


            case MessageType.SendSuccess:
                message = "تم الارسال بنجاح";
                title = "نجاح";
                icon = MessageBoxIcon.Information;
                break;

                case MessageType.SendError:
                message = "حدث خطاء في عملية الارسال";
                title = "خطاء";
                icon = MessageBoxIcon.Error;
                break;


            case MessageType.Exists:
                message = "هذا العنصر موجود بالفعل";
                title = "خطاء";
                icon = MessageBoxIcon.Error;
                break;


        }

        XtraMessageBox.Show(message, title, buttons, icon);
    }

    public enum MessageType
    {
        Save,
        Update,
        Delete,
        Error,
        ChoiceElement,
        SendSuccess,
        SendError,
        Exists
    }

    public enum ConfirmationType
    {
        ConfirmDelete,
        ConfirmSave,
        ConfirmUpdate
    }
}
