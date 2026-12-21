using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZInterpolationEntityData")]
	public class PVZInterpolationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZInterpolation";
		public override dynamic Realm => Data.Realm;

		public PVZInterpolationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

