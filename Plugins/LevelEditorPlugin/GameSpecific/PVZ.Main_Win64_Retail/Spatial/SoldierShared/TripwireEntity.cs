using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TripwireEntityData")]
	public class TripwireEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public TripwireEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

