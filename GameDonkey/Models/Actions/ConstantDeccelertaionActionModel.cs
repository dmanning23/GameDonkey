using System;
using System.Xml;
using Vector2Extensions;
using XmlBuddy;

namespace GameDonkeyLib
{
    public class ConstantDeccelerationActionModel : BaseActionModel, IDirectionalActionModel
    {
        #region Properties

        public override EActionType ActionType
        {
            get
            {
                return EActionType.ConstantDecceleration;
            }
        }

        public float MinYVelocity { get; set; }
        public DirectionActionModel Direction { get; set; }
        public bool DragAlongVelocity { get; set; } = false;

        #endregion //Properties

        #region Initialization

        public ConstantDeccelerationActionModel()
        {
            Direction = new DirectionActionModel();
        }

        public ConstantDeccelerationActionModel(ConstantDeccelerationAction action) : base(action)
        {
            MinYVelocity = action.MinYVelocity;
            DragAlongVelocity = action.DragAlongVelocity;
            Direction = new DirectionActionModel(action.Velocity);
        }

        public ConstantDeccelerationActionModel(BaseAction action) : this(action as ConstantDeccelerationAction)
        {
        }

        #endregion //Initialization

        #region Methods

        public override void ParseXmlNode(XmlNode node)
        {
            //what is in this node?
            var name = node.Name;
            var value = node.InnerText;

            switch (name.ToLower())
            {
                case "minyvelocity":
                    {
                        MinYVelocity = Convert.ToSingle(value);
                    }
                    break;
                case "velocity":
                    {
                        Direction.Velocity = value.ToVector2();
                        Direction.DirectionType = EDirectionType.Relative;
                    }
                    break;
                case "dragalongvelocity":
                    {
                        DragAlongVelocity = Convert.ToBoolean(value);
                    }
                    break;
                case "direction":
                    {
                        XmlFileBuddy.ReadChildNodes(node, Direction.ParseXmlNode);
                    }
                    break;
                default:
                    {
                        base.ParseXmlNode(node);
                    }
                    break;
            }
        }

        protected override void WriteActionXml(XmlTextWriter xmlWriter)
        {
            xmlWriter.WriteAttributeString("MinYVelocity", MinYVelocity.ToString());
            xmlWriter.WriteAttributeString("DragAlongVelocity", DragAlongVelocity.ToString());
            Direction.WriteXmlNodes(xmlWriter);
        }

        #endregion //Methods
    }
}
