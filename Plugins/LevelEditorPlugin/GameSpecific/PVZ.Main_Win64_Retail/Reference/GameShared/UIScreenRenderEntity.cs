using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "UIScreenRenderEntityData")]
	public class UIScreenRenderEntity : LogicReferenceObject
	{
		public new dynamic Data => data;

		public UIScreenRenderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
