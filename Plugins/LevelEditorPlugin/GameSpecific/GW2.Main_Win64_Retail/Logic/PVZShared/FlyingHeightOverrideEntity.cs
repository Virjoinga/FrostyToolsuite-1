using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FlyingHeightOverrideEntityData")]
	public class FlyingHeightOverrideEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FlyingHeightOverride";

		public FlyingHeightOverrideEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

