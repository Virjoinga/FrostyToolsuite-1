using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZHumanPlayerProxyEntityData")]
	public class PVZHumanPlayerProxyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZHumanPlayerProxy";

		public PVZHumanPlayerProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

