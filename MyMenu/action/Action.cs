
namespace MyMenu.action
{
    public interface Action
    {
        void execute();

         string name
        {
            get;
            set;
        }


         string keyChar
         {
             get;
             set;
         }

    }
}
