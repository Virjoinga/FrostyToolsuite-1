using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HumanPlayerEntityData")]
	public class HumanPlayerEntity : HumanPlayerProxyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "HumanPlayer";

		public HumanPlayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

