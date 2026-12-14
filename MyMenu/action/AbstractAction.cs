
namespace MyMenu.action
{
    public abstract class  AbstractAction : Action
    {

       public string name
        {
            get;
            set;
        }

       public string keyChar
       {
           get;
           set;
       }

        public virtual void execute() { }


        public override string ToString()
        {
            return name;
        }
       
    }
}
