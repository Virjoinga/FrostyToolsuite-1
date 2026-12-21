using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "VectorMathOpEntityData")]
	public class VectorMathOpEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VectorMathOp";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				switch (EbxHelper.EnumName(Data.MathOperator))
                {
					case "VectorMathOp_Add":
					case "VectorMathOp_Subtract":
					case "VectorMathOp_Cross":
						outProperties.Add(new ConnectionDesc($"In1_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"In2_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"Out_Vec3", Direction.Out, EbxHelper.GetType("Vec3")));
						break;
					case "VectorMathOp_MultiplyByFloat":
					case "VectorMathOp_DivideByFloat":
						outProperties.Add(new ConnectionDesc($"In1_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"In2_Float", Direction.In, typeof(float)));
						outProperties.Add(new ConnectionDesc($"Out_Vec3", Direction.Out, EbxHelper.GetType("Vec3")));
						break;
					case "VectorMathOp_Dot":
						outProperties.Add(new ConnectionDesc($"In1_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"In2_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"Out_Float", Direction.Out, typeof(float)));
						break;
					case "VectorMathOp_Length":
						outProperties.Add(new ConnectionDesc($"In1_Vec3", Direction.In, EbxHelper.GetType("Vec3")));
						outProperties.Add(new ConnectionDesc($"Length_Float", Direction.Out, typeof(float)));
						outProperties.Add(new ConnectionDesc($"Normal_Vec3", Direction.Out, EbxHelper.GetType("Vec3")));
						break;
				}
				return outProperties;
			}
		}
		public override IEnumerable<string> HeaderRows
        {
			get => new List<string>()
			{
				Data.MathOperator.ToString()
			};
        }

        public VectorMathOpEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

