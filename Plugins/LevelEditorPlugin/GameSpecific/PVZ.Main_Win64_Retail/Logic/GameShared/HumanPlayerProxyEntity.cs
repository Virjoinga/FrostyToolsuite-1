using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HumanPlayerProxyEntityData")]
	public class HumanPlayerProxyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "HumanPlayerProxy";

		public HumanPlayerProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

