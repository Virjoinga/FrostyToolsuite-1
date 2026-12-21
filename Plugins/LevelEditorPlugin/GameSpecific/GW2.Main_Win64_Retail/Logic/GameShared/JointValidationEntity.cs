using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "JointValidationEntityData")]
	public class JointValidationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "JointValidation";
		public override dynamic Realm => Data.Realm;

		public JointValidationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

