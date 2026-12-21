using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AntAnimatableEntityData")]
	public class AntAnimatableEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntAnimatable";
		public override dynamic Realm => Data.Realm;

		public AntAnimatableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

