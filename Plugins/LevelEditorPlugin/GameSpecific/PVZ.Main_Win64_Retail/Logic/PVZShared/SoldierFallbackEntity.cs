using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierFallbackEntityData")]
	public class SoldierFallbackEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierFallback";

		public SoldierFallbackEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

