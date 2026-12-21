using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TeamSetupControlEntityData")]
	public class TeamSetupControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamSetupControl";

		public TeamSetupControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

