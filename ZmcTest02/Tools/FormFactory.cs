using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace ZmcTest02
{
    public class FormFactory
    {
        private static Form form;
        private static List<Form> forms = new List<Form>();
        private static List<Type> formTypes;

        static FormFactory()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            formTypes = assembly.GetTypes().ToList();
        }

        public static Form CreateForm(string formName)
        {
            try
            {
                // 先强制隐藏所有窗体（带日志验证）
                HideFormAll();

                formName = (formName == "") ? "FrmNone" : formName;
                form = forms.Find(p => p.Name == formName);

                if (form == null)
                {
                    Type type = formTypes.Find(p => p.Name == formName);
                    if (type == null)
                    {
                        // 找不到对应类型时使用默认表单
                        form = (Form)Activator.CreateInstance(typeof(FrmNone));
                    }
                    else
                    {
                        // 找到类型时创建对应实例
                        form = (Form)Activator.CreateInstance(type);
                    }
                    forms.Add(form);
                }


                return form;

            }
            catch (ReflectionTypeLoadException)
            {
                return null;
            }
        }

        public static void HideFormAll()
        {
            // 2. 遍历所有存活的窗体，强制隐藏
            foreach (var form in forms.ToArray())  // 用ToArray()创建副本，确保遍历所有
            {
                
                    form.Hide();

            }
        }
    }
}
